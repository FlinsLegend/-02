namespace test;

class Validator<T>
{
    // Два параллельных списка: имена правил и их методы проверки
    private List<string> names = new List<string>();
    private List<Validator<T>> validators1 = new List<Validator<T>>();

    public void AddRule(string name, Validator<T> validators1)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название правила не может быть пустым.");
        if (validators1 == null)
            throw new ArgumentNullException("validators1");

        names.Add(name);
        validators1.Add(validators1);
    }

    public bool RemoveRule(string name)
    {
        for (int i = 0; i < names.Count; i++)
        {
            if (names[i] == name)
            {
                names.RemoveAt(i);
                validators1.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public List<string> GetRuleNames()
    {
        return new List<string>(names);
    }

    public List<ValidationResult> Validate(T obj)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        for (int i = 0; i < validators1.Count; i++)
        {
            ValidationResult result = validators1[i](obj);
            if (result != null)
                errors.Add(result);
        }
        return errors;
    }
}