using System;using System.Collections.Generic;using System.Globalization;
static class VideoFrameRate {
 public static double Parse(object value){if(value==null)return 0;string text=Convert.ToString(value,CultureInfo.InvariantCulture);string[] parts=text.Split('/');double a,b=1;if(!Double.TryParse(parts[0],NumberStyles.Float,CultureInfo.InvariantCulture,out a))return 0;if(parts.Length>1&&(!Double.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out b)||b==0))return 0;double result=a/b;return !Double.IsNaN(result)&&!Double.IsInfinity(result)&&result>0&&result<=1000?result:0;}
 public static double FromStream(Dictionary<string,object> stream){object value;double fps=stream.TryGetValue("avg_frame_rate",out value)?Parse(value):0;if(fps<=0&&stream.TryGetValue("r_frame_rate",out value))fps=Parse(value);return fps;}
}
