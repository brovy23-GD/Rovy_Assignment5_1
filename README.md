<div align="center">

![Banner](assets/banner.svg)

![C#](https://img.shields.io/badge/C%23-Algorithms-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![LeetCode](https://img.shields.io/badge/LeetCode-%239%20%7C%20%23217-FFA116?style=for-the-badge&logo=leetcode&logoColor=white)
![Algorithms](https://img.shields.io/badge/Algorithms-Big%20O-2563EB?style=for-the-badge)
![Data Structures](https://img.shields.io/badge/Data%20Structures-HashSet-0891B2?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-58a6ff?style=for-the-badge)

</div>

---

## 📋 Executive Summary

**Rovy Assignment 5.1** is a C# console application containing three algorithm problems:

1. **Palindrome Number:** determines whether an integer reads the same forward and backward by reversing only half of the number.
2. **Sum of Individual Digits:** repeatedly uses modulo and integer division to total every digit.
3. **Contains Duplicate:** uses a `HashSet<int>` to detect repeated values in average O(n) time.

The project emphasizes clean C# methods, readable variable names, edge-case handling, pseudocode, dry-run tracing, data structures, and Big O analysis.

---

## 🧩 Problems

| # | Problem | Main Pattern | Time | Space |
|---|---------|--------------|------|-------|
| 1 | [Palindrome Number](#-problem-1--palindrome-number) | Math / Reverse Half | O(log n) | O(1) |
| 2 | [Sum of Digits](#-problem-2--sum-of-individual-digits) | Modulo / Division | O(d) | O(1) |
| 3 | [Contains Duplicate](#-problem-3--contains-duplicate) | HashSet | O(n) average | O(n) |

`d` represents the number of digits in the integer.

---

## 🏗️ Architecture

```mermaid
flowchart TD
    A["Program.cs<br/>Input + sample output"] --> B["Solutions.cs"]
    B --> C["IsPalindrome(int x)<br/>Reverse half"]
    B --> D["SumDigits(int number)<br/>Modulo + division"]
    B --> E["ContainsDuplicate(int[] nums)<br/>HashSet lookup"]
    C --> F["bool result"]
    D --> G["int sum"]
    E --> H["bool result"]
```

---

## 📁 Project Structure

```text
Rovy_Assignment5_1/
├── assets/
│   ├── banner.svg
│   ├── whiteboard-palindrome.svg
│   ├── whiteboard-sum-digits.svg
│   └── whiteboard-contains-duplicate.svg
├── Program.cs
├── Solutions.cs
├── Rovy.Assignment5_1.csproj
├── .gitignore
├── LICENSE
└── README.md
```

---

# 🔁 Problem 1 — Palindrome Number

Given an integer `x`, return `true` when it reads the same from left to right and right to left.

### Examples

```text
Input:  121
Output: true

Input:  -121
Output: false

Input:  10
Output: false
```

## Whiteboard

![Palindrome Whiteboard](assets/whiteboard-palindrome.svg)

## Clarifying Questions

- Should negative values return `false`? **Yes.**
- Should `0` count as a palindrome? **Yes.**
- May I convert the integer to a string? This solution avoids conversion.
- Do I need to guard against overflow? Reversing only half avoids full-reversal overflow.

## Algorithm Flow

```mermaid
flowchart TD
    A["Start with integer x"] --> B{"x < 0 OR<br/>ends in 0 but x != 0?"}
    B -->|"Yes"| C["Return false"]
    B -->|"No"| D["reversedHalf = 0"]
    D --> E{"x > reversedHalf?"}
    E -->|"Yes"| F["lastDigit = x % 10"]
    F --> G["reversedHalf = reversedHalf * 10 + lastDigit"]
    G --> H["x = x / 10"]
    H --> E
    E -->|"No"| I{"x == reversedHalf<br/>OR x == reversedHalf / 10?"}
    I -->|"Yes"| J["Return true"]
    I -->|"No"| K["Return false"]
```

## Dry-Run Trace — `1221`

| Step | Remaining `x` | `reversedHalf` | Action |
|------|---------------|----------------|--------|
| Start | 1221 | 0 | Initialize |
| 1 | 122 | 1 | Move last digit `1` |
| 2 | 12 | 12 | Move last digit `2` |
| Compare | 12 | 12 | Equal → `true` |

For an odd-length number such as `121`, the reversed half contains the middle digit. Dividing `reversedHalf` by `10` removes it before comparison.

## Pseudocode

```text
FUNCTION IsPalindrome(x)

    IF x is negative
        RETURN false

    IF x ends in zero AND x is not zero
        RETURN false

    SET reversedHalf to 0

    WHILE x is greater than reversedHalf
        SET lastDigit to x MOD 10
        SET reversedHalf to reversedHalf * 10 + lastDigit
        SET x to x DIV 10

    IF x equals reversedHalf
        RETURN true

    IF x equals reversedHalf DIV 10
        RETURN true

    RETURN false
```

## C# Method

```csharp
public static bool IsPalindrome(int x)
{
    if (x < 0 || (x % 10 == 0 && x != 0))
    {
        return false;
    }

    int reversedHalf = 0;

    while (x > reversedHalf)
    {
        int lastDigit = x % 10;
        reversedHalf = reversedHalf * 10 + lastDigit;
        x /= 10;
    }

    return x == reversedHalf || x == reversedHalf / 10;
}
```

## Complexity

| Metric | Value | Reason |
|--------|-------|--------|
| Time | O(log n) | Processes approximately half of the decimal digits |
| Space | O(1) | Uses a fixed number of integer variables |

## Whiteboard Talk Track

> “I’ll first handle negatives and nonzero values ending in zero. Then I’ll reverse only the second half of the number. Each loop takes the last digit with modulo ten, appends it to `reversedHalf`, and removes it from `x` using integer division. At the halfway point, I compare both halves. For an odd number of digits, I remove the unpaired middle digit before comparing.”

---

# ➕ Problem 2 — Sum of Individual Digits

Create a function that returns the sum of every digit in a given integer.

### Example

```text
Input:  1234
Output: 10
```

## Whiteboard

![Sum of Digits Whiteboard](assets/whiteboard-sum-digits.svg)

## Clarifying Questions

- Should negative values be supported? **Yes; use the absolute value.**
- What should `0` return? **0.**
- Should the method return a value or print it? The method returns the sum; `Main` handles output.

## Algorithm Flow

```mermaid
flowchart TD
    A["Start with number"] --> B["remainingNumber = absolute value"]
    B --> C["sum = 0"]
    C --> D{"remainingNumber > 0?"}
    D -->|"Yes"| E["lastDigit = remainingNumber % 10"]
    E --> F["sum = sum + lastDigit"]
    F --> G["remainingNumber = remainingNumber / 10"]
    G --> D
    D -->|"No"| H["Return sum"]
```

## Dry-Run Trace — `1234`

| Remaining number | Last digit | Running sum |
|------------------|------------|-------------|
| 1234 | 4 | 4 |
| 123 | 3 | 7 |
| 12 | 2 | 9 |
| 1 | 1 | 10 |
| 0 | — | Return `10` |

## Pseudocode

```text
FUNCTION SumDigits(number)

    SET sum to 0
    SET remainingNumber to ABSOLUTE VALUE of number

    WHILE remainingNumber is greater than 0
        SET lastDigit to remainingNumber MOD 10
        ADD lastDigit to sum
        SET remainingNumber to remainingNumber DIV 10

    RETURN sum
```

## C# Method

```csharp
public static int SumDigits(int number)
{
    int sum = 0;
    long remainingNumber = Math.Abs((long)number);

    while (remainingNumber > 0)
    {
        int lastDigit = (int)(remainingNumber % 10);
        sum += lastDigit;
        remainingNumber /= 10;
    }

    return sum;
}
```

## Why Cast to `long` First?

`Math.Abs(int.MinValue)` cannot fit in an `int`. Casting to `long` before taking the absolute value safely handles the entire `int` range.

## Complexity

| Metric | Value | Reason |
|--------|-------|--------|
| Time | O(d) | Visits each digit once |
| Space | O(1) | Uses a fixed number of variables |

## Whiteboard Talk Track

> “I’ll repeatedly extract the last digit using modulo ten, add it to a running total, and remove that digit using integer division by ten. I’ll use the absolute value so negative inputs work. The loop runs once per digit, giving O(d) time and O(1) space.”

---

# 🔍 Problem 3 — Contains Duplicate

Given an integer array, return `true` when any value appears at least twice. Return `false` when every element is distinct.

### Examples

```text
[1, 2, 3, 1]                   → true
[1, 2, 3, 4]                   → false
[1, 1, 1, 3, 3, 4, 3, 2, 4]  → true
```

## Whiteboard

![Contains Duplicate Whiteboard](assets/whiteboard-contains-duplicate.svg)

## Clarifying Questions

- Can the array be empty? **Yes; return `false`.**
- Can values be negative? **Yes; `HashSet<int>` supports them.**
- Should the method return immediately after finding a duplicate? **Yes.**
- Is extra memory allowed? This O(n) solution uses a set.

## Algorithm Flow

```mermaid
flowchart TD
    A["Create empty HashSet seenNumbers"] --> B["Read next number"]
    B --> C{"seenNumbers.Add(number)<br/>returns false?"}
    C -->|"Yes — already exists"| D["Return true"]
    C -->|"No — added successfully"| E{"More numbers?"}
    E -->|"Yes"| B
    E -->|"No"| F["Return false"]
```

## Dry-Run Trace — `[1, 2, 3, 1]`

| Number | Set before | `Add` result | Action |
|--------|------------|--------------|--------|
| 1 | `{ }` | `true` | Add 1 |
| 2 | `{1}` | `true` | Add 2 |
| 3 | `{1,2}` | `true` | Add 3 |
| 1 | `{1,2,3}` | `false` | Duplicate → return `true` |

## Pseudocode

```text
FUNCTION ContainsDuplicate(nums)

    CREATE an empty HashSet called seenNumbers

    FOR EACH number in nums
        IF adding number to seenNumbers fails
            RETURN true

    RETURN false
```

## C# Method

```csharp
public static bool ContainsDuplicate(int[] nums)
{
    ArgumentNullException.ThrowIfNull(nums);

    HashSet<int> seenNumbers = new();

    foreach (int number in nums)
    {
        if (!seenNumbers.Add(number))
        {
            return true;
        }
    }

    return false;
}
```

## Brute Force Alternative

```text
FOR i from 0 to length - 1
    FOR j from i + 1 to length - 1
        IF nums[i] equals nums[j]
            RETURN true
RETURN false
```

The nested-loop approach uses O(1) additional space but requires O(n²) time.

## Complexity

| Approach | Time | Space |
|----------|------|-------|
| Nested loops | O(n²) | O(1) |
| **HashSet solution** | **O(n) average** | **O(n)** |

## Whiteboard Talk Track

> “I’ll use a HashSet because it provides average constant-time membership checks. As I scan the array, I try to add each number. `HashSet.Add` returns false when the number already exists, so I can immediately return true. If the loop finishes, every value was distinct.”

---

## 🧭 Class Diagram

```mermaid
classDiagram
    class Program {
        -Main() void
    }

    class Solutions {
        +IsPalindrome(int x) bool
        +SumDigits(int number) int
        +ContainsDuplicate(int[] nums) bool
    }

    Program --> Solutions : calls
```

---

## ⚖️ Complexity Comparison

| Problem | Approach | Time | Space |
|---------|----------|------|-------|
| Palindrome | Reverse half of integer | O(log n) | O(1) |
| Sum of Digits | Modulo and division | O(d) | O(1) |
| Contains Duplicate | HashSet | O(n) average | O(n) |

---

## 🖥️ Sample Output

```text
==================================================
 Rovy Assignment 5.1
 Palindrome | Sum of Digits | Contains Duplicate
==================================================

Problem 1: Palindrome Number
Input:  121
Output: True

Problem 2: Sum of Individual Digits
Enter a number: 1234
The sum of the digits of the number 1234 is: 10

Problem 3: Contains Duplicate
Input:  [1, 2, 3, 1]
Output: True

Input:  [1, 2, 3, 4]
Output: False

Input:  [1, 1, 1, 3, 3, 4, 3, 2, 4, 2]
Output: True
```

---

## ▶️ How to Run

### Visual Studio

1. Open `Rovy.Assignment5_1.csproj`.
2. Allow Visual Studio to restore the project.
3. Press **Ctrl + F5** to run without debugging.
4. Enter a number when prompted for Problem 2.

### .NET CLI

```bash
git clone https://github.com/brovy23-GD/Rovy_Assignment5_1.git
cd Rovy_Assignment5_1
dotnet run
```

---

## 🛠️ Technologies

| Technology | Purpose |
|------------|---------|
| C# | Core programming language |
| .NET 10 | Console runtime and project SDK |
| `HashSet<int>` | Average O(1) duplicate detection |
| Mermaid | GitHub-rendered flowcharts and class diagram |
| SVG | Banner and whiteboard visuals |
| Git / GitHub | Version control and portfolio hosting |

---

## 🔑 Key Concepts

- **Integer math:** `% 10` extracts the last digit and `/ 10` removes it.
- **Reverse-half palindrome:** avoids converting to a string and avoids reversing the entire integer.
- **HashSet uniqueness:** `Add` returns `false` when an item already exists.
- **Early return:** stops processing immediately after the answer is known.
- **Separation of concerns:** `Program` handles input/output while `Solutions` holds reusable algorithms.
- **Big O analysis:** compares runtime and additional memory requirements.
- **Edge cases:** negative integers, zero, empty arrays, duplicate values, and the full `int` range.

---

## 👤 Author

**Bobby Rovy**  
U.S. Army Veteran · MSSA Cloud Application Development · C#/.NET & Azure Developer

[![GitHub](https://img.shields.io/badge/GitHub-brovy23--GD-181717?style=for-the-badge&logo=github)](https://github.com/brovy23-GD)

---

<div align="center">

*Built as part of Bobby Rovy's C# coursework — Assignment 5.1*

</div>
