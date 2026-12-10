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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class CreateTextSettings : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Text
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// Origin. Valid values: TOP_LEFT, BOTTOM_LEFT, TOP_RIGHT, BOTTOM_RIGHT.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// The watermark's horizontal distance from the origin as a percentage of the video width. Value range: 0-100. Default: 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPos")]
        public long? XPos{ get; set; }

        /// <summary>
        /// The watermark's vertical distance from the origin as a percentage of the video height. Value range: 0-100. Default: 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPos")]
        public long? YPos{ get; set; }

        /// <summary>
        /// Font size. Value range: 25-50.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontSize")]
        public long? FontSize{ get; set; }

        /// <summary>
        /// Font color, which is an RGB color value. Default value: 0x000000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontColor")]
        public string FontColor{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "XPos", this.XPos);
            this.SetParamSimple(map, prefix + "YPos", this.YPos);
            this.SetParamSimple(map, prefix + "FontSize", this.FontSize);
            this.SetParamSimple(map, prefix + "FontColor", this.FontColor);
        }
    }
}

