# Backend QA Assessment Instructions

## 1. Repository Access

Fetch the assessment repository from:

```
<REPOSITORY_URL_TBD>
```

Clone using your preferred Git client. Work from a feature branch you create locally.

## 2. Assessment Overview

The API exposes Collatz sequence generation over HTTP. Input is a positive integer (of arbitrary size) supplied as a path segment `/Collatz/{value}`. Implementation resides in two layers:

- Core (`Collatz.Core`): generic interface plus `ulong` and `BigInteger` generators.
- API (`Collatz.Api`): controller, internal service for input parsing / routing, and standardized response envelope.

The single API endpoint returns an envelope with an array of stringified integers in the data property.

### Task

Your task is to improve test coverage in the existing unit, and integration test projects `Collatz.Core.UnitTests` & `Collatz.Api.IntegrationTests`.

### Domain

The scenario is based on the [Collatz conjecture](https://en.wikipedia.org/wiki/Collatz_conjecture).

Given a starting positive integer N ( > 0), the collatz algorithm produces a series of integers based on the following logic:

* If N is even: next = N /2
* If N is odd: next =3 * N +1.
* Continue until the value reaches 1 (inclusive in output).
* The Collatz conjecture (as yet unproven) is that for any integer input N the sequence always ends in the loop 1, 4, 2, 1 (reaching 1 terminates the sequence).

### Notes

* Focus on the acceptance criteria. The acceptance criteria are in no particular order and prioritization is up to you.
* Digging deeply into the Collatz conjecture itself is not required, although some fact gathering could perhaps be useful. If time-constrained, explaining what you would like to do in that regard is sufficient.
* Explain your thinking and what you are planning to do as you go.
* Are there any tests you would like to add based on your own experience (even outside the acceptance criteria)? 

### Response Envelope (DTO Contract)

All responses (success or error) must serialize as snake_case JSON with null properties omitted, using the schema:

```
{
 "is_success": boolean,
 "error_message": string|null,
 "error_details": string|null,
 "data": array<string>|null
}
```

- Success: `is_success = true`, `data` holds the sequence as an array of stringified integers; error fields null.
- Error: `is_success = false`, `data = null`, error fields populated (currently `error_details` includes exception type / stack trace via middleware).

### Acceptance Criteria

1. GET `/Collatz/{value}` with a positive integer (of arbitrary size) returns 200 and a successful envelope containing the full sequence ending at 1.
2. Make sure invalid input is handled appropriately.
3. The API host should choose the faster ulong implementation for speed for "small" input values and switch seamlessly to the more costly BigInteger implementation when required.
4. All responses whether successful or not conform to the established Response Envelope (see above).
5. The output for a known small input (e.g.,6) matches the canonical Collatz sequence for that input: [6,3,10,5,16,8,4,2,1].

**Good luck.**
