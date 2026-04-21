using System.Text.RegularExpressions;

namespace WebAPI.Parameters
{
    public class NewsSelectParameter
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime? StartDateTime { get; set; }
        public int? minclick { get; set; } 
        public int? maxclick { get; set; }

        private string _Click;

        public string Click
        { 
            get { return _Click; }
            set
            {
                Regex regex = new Regex(@"^\d*-\d$");
                if (regex.Match(value).Success)
                {
                    minclick = int.Parse(value.Split('-')[0]);
                    maxclick = int.Parse(value.Split('-')[1]);
                }
                _Click = value;
            }
        }

    }
}
