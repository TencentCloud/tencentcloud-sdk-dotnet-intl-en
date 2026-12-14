/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AigcVideoTaskUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of input tokens.</p><p>This value is valid only when the omni version of GV is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public long? InputTokens{ get; set; }

        /// <summary>
        /// <p>Number of tokens generated during thinking.</p><p>This value is valid only when the omni version of GV is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThoughtTokens")]
        public long? ThoughtTokens{ get; set; }

        /// <summary>
        /// <p>Number of input images.</p><p>This value is valid only when Hailuo (H3/H3-Max) or wand-vega-video (1.0-lite) is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputImageCount")]
        public long? InputImageCount{ get; set; }

        /// <summary>
        /// <p>Duration of the input video.</p><p>Unit: seconds.</p><p>This value is valid only when Hailuo (H3/H3-Max), wand-vega-video (1.0-lite/1.0-pro/1.5-pro), or Wan (3.0/3.0-prime) is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputSeconds")]
        public long? InputSeconds{ get; set; }

        /// <summary>
        /// <p>Duration of the output video.</p><p>Unit: seconds.</p><p>This value is valid for all model versions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputSeconds")]
        public long? OutputSeconds{ get; set; }

        /// <summary>
        /// <p>Total duration of input and output, in seconds.</p><p>Default value: seconds.</p><p>This value is valid only when Hailuo (H3/H3-Max), wand-vega-video (1.0-lite/1.0-pro/1.5-pro), or Wan (3.0/3.0-prime) is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalSeconds")]
        public long? TotalSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "ThoughtTokens", this.ThoughtTokens);
            this.SetParamSimple(map, prefix + "InputImageCount", this.InputImageCount);
            this.SetParamSimple(map, prefix + "InputSeconds", this.InputSeconds);
            this.SetParamSimple(map, prefix + "OutputSeconds", this.OutputSeconds);
            this.SetParamSimple(map, prefix + "TotalSeconds", this.TotalSeconds);
        }
    }
}

