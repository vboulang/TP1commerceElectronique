namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Data
{
	public class ItBookResponse
	{
		public string Error { get; set; }
		public string Total { get; set; }
		public List<ItBook> Books { get; set; }
	}
	public class ItBook
	{
		public string Title { get; set; }
		public string Subtitle { get; set; }
		public string Isbn13 { get; set; }
		public string Price { get; set; }
		public string Image { get; set; }
		public string Url { get; set; }
	}
}