namespace Lab5
{
    internal class resBMP
    {
        private static System.Resources.ResourceManager manager =
            new System.Resources.ResourceManager("Lab5.resBMP", typeof(resBMP).Assembly);

        internal static System.Drawing.Bitmap ImageExample
        {
            get { return (System.Drawing.Bitmap)manager.GetObject("ImageExample"); }
        }
    }
}
