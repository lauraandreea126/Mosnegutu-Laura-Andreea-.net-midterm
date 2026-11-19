# DECISIONS

Answer **yourself**, in your own words, in 3–5 sentences per question.
Refer to concrete files and classes from your own repo (for example `Features/Bookings/CreateBooking/...`).
An unanswered question gives 0 points.

## 1. A rule you moved
Pick one business rule (R1–R8). In which file did it live in the starter and in which file does it live now? Why there?

_(your answer here)_

## 2. Result instead of an exception
result is better because an occupied room is a normal business situation, not an unexpected error. the domain returns an error instead of throwing an exception. the handler checks the result and the endpoint converts the error into an http response.
_(your answer here)_

## 3. Who knows about EF Core?
Which classes in your project know about EF Core and which do not? What do you gain and what do you pay with Repository + Unit of Work?

_(your answer here)_

## 4. The flow of a request
post /api/rooms/{roomid}/bookings
        |
        v
[createbookingendpoint.cs]
        |
        v
[createbookinghandler.cs]
        |
        v
[roomrepository.cs]
        |
        v
[room / booking domain]
        |
        v
[iunitofwork]
        |
        v
[dbcontext]
        |
        v
sqlite database

_(your answer here)_

## 5. What you rejected from what the AI gave you
Give a concrete example of code or an idea proposed by the AI that you corrected or rejected, and say why.

_(your answer here)_

## 6. If you had 30 more minutes
i would add more tests and verify all error cases. i would also improve the validation and check the database operations. the main risk left is that some edge cases may not be fully tested.
_(your answer here)_
