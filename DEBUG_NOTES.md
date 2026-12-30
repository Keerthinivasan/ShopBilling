\# ShopBilling - Debugging Notes



\## Bug 1: NullReferenceException



\- \*\*Cause:\*\* Calling ToUpper() on a null coupon.

\- \*\*Debugging technique:\*\* Breakpoint and variable inspection.

\- \*\*Fix:\*\* Replaced coupon.ToUpper() with coupon?.ToUpper().

\- \*\*Result:\*\* Null coupons are handled safely.



\## Bug 2: Incorrect Loop Index



\- \*\*Cause:\*\* The loop started at index 1 instead of 0.

\- \*\*Debugging technique:\*\* Breakpoint and Step Over (F10).

\- \*\*Fix:\*\* Changed the starting index from 1 to 0.

\- \*\*Result:\*\* All cart items are included in the subtotal.



\## Bug 3: Incorrect Discount Condition



\- \*\*Cause:\*\* The condition excluded subtotals equal to 1000.

\- \*\*Debugging technique:\*\* Conditional expression inspection.

\- \*\*Fix:\*\* Changed subtotal > 1000 to subtotal >= 1000.

\- \*\*Result:\*\* Eligible customers qualify for the discount.



\## Bug 4: Integer Division



\- \*\*Cause:\*\* Integer division of 10 / 100 returned 0.

\- \*\*Debugging technique:\*\* Watch window expression evaluation.

\- \*\*Fix:\*\* Replaced the calculation with subtotal \* 10m / 100m.

\- \*\*Result:\*\* The correct 10% discount is calculated.



\## Bug 5: Incorrect GST Calculation



\- \*\*Cause:\*\* GST was calculated before subtracting the discount.

\- \*\*Debugging technique:\*\* Breakpoint and variable inspection.

\- \*\*Fix:\*\* Calculated GST on the discounted subtotal.

\- \*\*Result:\*\* The correct final bill amount is calculated.



\## Expected Final Output



| Bill | Subtotal | Discount | Total |

|---|---:|---:|---:|

| Bill 1 | 1600.00 | 0.00 | 1888.00 |

| Bill 2 | 1000.00 | 100.00 | 1062.00 |

| Bill 3 | 50.00 | 0.00 | 59.00 |



\## Tools Used



\- Visual Studio Community

\- .NET CLI

\- C#

\- Git and GitHub

\- Breakpoints

\- Watch Window

\- Step Over (F10)



\## Feature Branch



feature/fix-billing



\## Conclusion



The five identified bugs were corrected to improve the accuracy and reliability of the ShopBilling application.

