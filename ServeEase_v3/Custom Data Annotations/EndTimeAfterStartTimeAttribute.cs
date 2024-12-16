namespace ServeEase_v3.Custom_Data_Annotations
{
    public class EndTimeAfterStartTimeAttribute: ValidationAttribute
    {
        private readonly string _startTimePropertyName;

        public EndTimeAfterStartTimeAttribute(string startTimePropertyName)
        {
            _startTimePropertyName = startTimePropertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var startTimeProperty = validationContext.ObjectType.GetProperty(_startTimePropertyName);

            if (startTimeProperty == null)
            {
                return new ValidationResult($"Unknown property: {_startTimePropertyName}");
            }

            var startTime = (TimeSpan)startTimeProperty.GetValue(validationContext.ObjectInstance);
            var endTime = (TimeSpan)value;

            if (endTime <= startTime)
            {
                return new ValidationResult(ErrorMessage ?? "End Working Hour must be later than Start Working Hour.");
            }

            return ValidationResult.Success;
        }
    }
}
