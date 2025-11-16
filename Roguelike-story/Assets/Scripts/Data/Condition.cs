using System;

/* json example
 {
  "varName": "session.test_counter",
  "op": ">=",
  "value": "10"
 }
 */
[Serializable]
public class Condition
{
    public string varName;
    public string op;
    public string value;
}