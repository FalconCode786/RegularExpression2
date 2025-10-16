

---

# 🔢 Scientific Notation Number Validator — C# Windows Forms App

A **C# Windows Forms Application** built using **Visual Studio 2022** that detects and validates **scientific notation numbers** such as `8e4`, `5e-2`, and `6e9`.
It uses **Regular Expressions (Regex)** to identify valid exponential numbers and display them neatly in the output box.

---

## 🚀 Features

* ✅ Detects **scientific notation numbers** (e.g., `8e4`, `1.23e5`, `5E-2`)
* ✅ Supports **optional decimal parts** (like `12.5e3`)
* ✅ Supports both **uppercase `E` and lowercase `e`**
* ✅ Recognizes optional exponent signs (`+` or `-`)
* ❌ Rejects non-numeric or incomplete values (e.g., `e5`, `5e`)
* 💬 Displays all valid numbers in a separate output box
* 🪟 Built with a simple and user-friendly **Windows Forms** interface

---

## 🧠 Regular Expression Used

```regex
^[0-9]+(\.[0-9]+)?[eE][+-]?[0-9]+$
```

### Explanation

| Part          | Meaning                                |
| ------------- | -------------------------------------- |
| `^[0-9]+`     | One or more digits before `e`          |
| `(\.[0-9]+)?` | Optional decimal point and digits      |
| `[eE]`        | Matches lowercase `e` or uppercase `E` |
| `[+-]?`       | Optional plus or minus sign after `e`  |
| `[0-9]+`      | One or more digits in the exponent     |
| `$`           | End of string                          |

---

## 🧩 Example Inputs

| Input               | Output                       |
| ------------------- | ---------------------------- |
| `8e4 5e-2 6e9`      | ✅ 8e4<br>✅ 5e-2<br>✅ 6e9     |
| `1.25e3 2E10 hello` | ✅ 1.25e3<br>✅ 2E10           |
| `5e e5 text`        | ❌ Invalid                    |
| `0.5e-3 10e+5 4E2`  | ✅ 0.5e-3<br>✅ 10e+5<br>✅ 4E2 |

---

## 🧮 Code Snippet

```csharp
Regex regex = new Regex(@"^[0-9]+(\.[0-9]+)?[eE][+-]?[0-9]+$");

foreach (string word in words)
{
    if (regex.IsMatch(word))
        textBox2.AppendText(word + Environment.NewLine);
}
```

---

## 🖥️ How It Works

1. Enter space-separated values in **TextBox1** (e.g., `8e4 5e-2 test 1.2e3`).
2. Click the **Validate** button.
3. All valid scientific notation numbers are displayed in **TextBox2**.
4. If none are found, a message box appears.

---

## ⚙️ Setup Instructions

1. Open **Visual Studio 2022**.
2. Create a new project → **Windows Forms App (.NET Framework)**.
3. Add:

   * `textBox1` → Input box
   * `textBox2` → Output box
   * `button1` → Validate button
4. Paste the code into `Form1.cs`.
5. Run (`F5`) and test with inputs like `8e4 5e-2 6e9`.

---

## 📂 Project Structure

```
📦 ScientificNotationValidator
 ┣ 📜 Form1.cs
 ┣ 📜 Form1.Designer.cs
 ┣ 📜 Program.cs
 ┗ 📜 README.md
```

---

## 💡 Future Enhancements

* Add **highlighting** for invalid numbers.
* Allow detection of **float and integer numbers** along with scientific notation.
* Enable **real-time validation** while typing.

---

## 👨‍💻 Author

**Muhammad Haseeb**
🎓 Computer Science Student


---


