namespace Versy.AST.Expressions;

public class CharExpression : Expression {
    public char value { get; set; }

    public CharExpression(char value) { this.value = value; }

    public void expression() { }
}
