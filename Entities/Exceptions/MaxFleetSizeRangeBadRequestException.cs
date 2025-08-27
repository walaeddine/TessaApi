namespace Entities.Exceptions;

public sealed class MaxFleetSizeRangeBadRequestException : BadRequestException
{
    public MaxFleetSizeRangeBadRequestException() : base("Max fleet size can't be less than min fleet size.")
    {
    }
}