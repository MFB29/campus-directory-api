"""Exercise all CRUD endpoints against a freshly seeded API instance."""
import json
import sys
from urllib.error import HTTPError
from urllib.parse import urljoin
from urllib.request import Request, urlopen


BASE_URL = sys.argv[1].rstrip("/") if len(sys.argv) > 1 else "http://localhost:5096"
SAMPLES = {
    "team-members": (
        dict(fullName="Morgan Smoke", birthdate="2005-09-14T00:00:00",
             collegeProgram="Information Technology", yearInProgram="Sophomore"),
        dict(yearInProgram="Junior"),
    ),
    "hobbies": (
        dict(name="Sketching", category="Creative", hoursPerWeek=4, isIndoor=True),
        dict(hoursPerWeek=6),
    ),
    "breakfast-foods": (
        dict(name="Granola", category="Cereal", prepMinutes=5, isVegetarian=True),
        dict(prepMinutes=7),
    ),
    "campus-clubs": (
        dict(name="Astronomy Club", category="Science",
             meetingLocation="Library", isAcceptingMembers=True),
        dict(isAcceptingMembers=False),
    ),
}


def request(method, path, status, payload=None):
    url = urljoin(BASE_URL + "/", path)
    body = json.dumps(payload).encode() if payload is not None else None
    headers = {"Content-Type": "application/json"} if body is not None else {}
    try:
        response = urlopen(Request(url, data=body, headers=headers, method=method), timeout=10)
    except HTTPError as error:
        response = error

    with response:
        raw = response.read()
        assert response.status == status, (method, path, response.status, status, raw)
        content_type = response.headers.get("Content-Type", "")
        result = json.loads(raw) if raw and "json" in content_type else raw
        return result, response.headers


def main():
    assert b"swagger" in request("GET", "/swagger/index.html", 200)[0].lower()
    spec = request("GET", "/swagger/v1/swagger.json", 200)[0]["paths"]
    assert len(spec) == 8, list(spec)

    for route, (payload, changes) in SAMPLES.items():
        base = f"/api/{route}"
        assert set(spec[base]) == {"get", "post"}
        assert set(spec[base + "/{id}"]) == {"put", "delete"}

        first_five = request("GET", base, 200)[0]
        assert [record["id"] for record in first_five] == [1, 2, 3, 4, 5]
        assert request("GET", base + "?id=0", 200)[0] == first_five
        assert request("GET", base + "?id=6", 200)[0]["id"] == 6
        request("GET", base + "?id=invalid", 400)
        request("POST", base, 400, {})

        created, headers = request("POST", base, 201, payload)
        item_id = created["id"]
        get_path = base + f"?id={item_id}"
        write_path = base + f"/{item_id}"
        assert urljoin(BASE_URL + "/", headers["Location"]) == BASE_URL + get_path
        assert all(created[key] == value for key, value in payload.items()), created
        try:
            assert request("GET", get_path, 200)[0] == created
            updated = payload | changes
            request("PUT", write_path, 204, updated)
            assert request("GET", get_path, 200)[0] == (created | updated)
        finally:
            request("DELETE", write_path, 204)

        request("GET", get_path, 404)
        request("PUT", write_path, 404, payload)
        request("DELETE", write_path, 404)
        print(f"Passed {route}")

    print("Passed NSwag discovery and CRUD on all four controllers.")


if __name__ == "__main__":
    main()
