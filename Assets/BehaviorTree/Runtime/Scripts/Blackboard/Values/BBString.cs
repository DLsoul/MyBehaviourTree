namespace MyBT
{
    [System.Serializable]
    public class BBString : BBSerializableValue<string>
    {
        public override string ValueTypeString => "String";
    }
}
