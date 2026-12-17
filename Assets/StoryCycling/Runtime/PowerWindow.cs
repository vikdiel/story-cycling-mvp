namespace StoryCycling
{
	internal sealed class PowerWindow
	{
		private float[] ring = new float[30];
		private int count = 0;
		private float sum = 0;
		private int index = 0;

		public float Add(float watts)
		{
			if (count < 30)
			{
				count++;
			}
			else
			{
				sum -= ring[index];
			}
			ring[index] = watts;
			sum += watts;
			index = (index + 1) % 30;
			return sum / count;
		}

		public void Reset()
		{
			count = 0;
			sum = 0;
			index = 0;
			for (int i = 0; i < 30; i++)
			{
				ring[i] = 0;
			}
		}
	}
}
