Coding Challenge

You are given a CSV file containing two columns: PostCode and Amount.
Your task is to write a C# console application that:

Reads the CSV file without using any external libraries.

Extracts the prefix of each postcode (the alphabetic + numeric part before the space).

Example: "SE15 2TH" → prefix = "SE15".

Groups the rows by this postcode prefix.

Calculates the average Amount for each prefix.

Outputs the results to the console in the format:

Prefix     Average
SE15       150
SE12       33


Coding Guidance

It should be a console application.

Do not use external CSV libraries. (LINQ is allowed.)

You do not need to use interfaces or OOP patterns; focus on solving the problem.

Example Input

| PostCode | Amount |
| -------- | ------ |
| SE15 2TH | 100    |
| SE15 5NY | 200    |
| SE12 8TW | 33     |

Expected Output

| Prefix | Average |
| ------ | ------- |
| SE15   | 150     |
| SE12   | 33      |
