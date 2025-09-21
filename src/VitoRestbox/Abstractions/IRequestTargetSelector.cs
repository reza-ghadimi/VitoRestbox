namespace VitoRestbox.Abstractions
{
	public interface IRequestTargetSelector
	{
		IRequestBuilder To(string? value = null);
	}
}
