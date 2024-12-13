public class Doctor
{
    private string _lastName;
    private string _initials;
    private string _office;
    private List<string> _appointmentTimes;
    private DoctorType _type;

    public string LastName
    {
        get { return _lastName; }
        set { _lastName = value; }
    }

    public string Initials
    {
        get { return _initials; }
        set { _initials = value; }
    }

    public string Office
    {
        get { return _office; }
        set { _office = value; }
    }

    public List<string> AppointmentTimes
    {
        get { return _appointmentTimes; }
        set { _appointmentTimes = value; }
    }

    public DoctorType Type
    {
        get { return _type; }
        set { _type = value; }
    }
}


public enum DoctorType
{
    Терапевт,
    Стоматолог,
    Хирург,
    Кардиолог,
    Офтальмолог,
    Дерматолог,
    Невролог,
    Гинеколог,
    Уролог,
    Ортопед,
    Педиатр,
    Пульмонолог,
    Эндокринолог,
    Оториноларинголог,
    Гастроэнтеролог,
    Ревматолог,
    Психиатр,
    Аллерголог,
    Иммунолог,
    Онколог,
    Травматолог,
    Нефролог
}

