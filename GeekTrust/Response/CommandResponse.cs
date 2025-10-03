namespace GeekTrust.Response
{
    public class CommandResponse
    {
        private readonly string _newFundName;
        private readonly string _existingFundName;
        private readonly decimal _overlapPercentage;
        private readonly string _errorMessage;

        public CommandResponse()
        {
        }

        public CommandResponse(string newFundName, string existingFundName, decimal overlapPercentage)
        {
            _newFundName = newFundName;
            _existingFundName = existingFundName;
            _overlapPercentage = overlapPercentage;
        }

        public CommandResponse(string errorMessage)
        {
            _errorMessage = errorMessage;
        }

        public bool ShouldSendToOutStream()
        {
            return _overlapPercentage > 0 || !string.IsNullOrEmpty(_errorMessage);
        }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(_errorMessage))
            {
                return _errorMessage;
            }
            return $"{_newFundName} {_existingFundName} {_overlapPercentage:F2}%";
        }
    }
}