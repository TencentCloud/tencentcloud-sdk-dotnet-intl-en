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

    public class WebVTTFontStyle : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Text color, 6 hexadecimal characters in RGB (not required #).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextColor")]
        public string TextColor{ get; set; }

        /// <summary>
        /// Background color, 6 hexadecimal characters in RGB (not required #)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundColor")]
        public string BackgroundColor{ get; set; }

        /// <summary>
        /// Background opacity parameter. A number from 0 to 100. The default value is 0 (fully transparent).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundAlpha")]
        public long? BackgroundAlpha{ get; set; }

        /// <summary>
        /// Font size, in vh (1% of height), default value 0 means auto.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontSize")]
        public long? FontSize{ get; set; }

        /// <summary>
        /// The position of the text box, default value AUTO, can be empty; it represents the percentage of video height and supports integers from 0 to 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Line")]
        public string Line{ get; set; }

        /// <summary>
        /// The alignment mode of the text box on the Line. Available values: START, CENTER, END. Default: START. Can be blank.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineAlignment")]
        public string LineAlignment{ get; set; }

        /// <summary>
        /// The position of the text box in another direction is a percentage of the video width or height, defaults to AUTO, and can be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public string Position{ get; set; }

        /// <summary>
        /// The alignment mode of the text box on Position. Available values: LINE_LEFT, LINE_RIGHT, CENTER, AUTO. Default value: AUTO. Can be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PositionAlignment")]
        public string PositionAlignment{ get; set; }

        /// <summary>
        /// The size of the text box, a percentage of video width/height, value (0, 100], default AUTO, can be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CueSize")]
        public string CueSize{ get; set; }

        /// <summary>
        /// Text alignment mode, available values START, CENTER, END, LEFT, RIGHT; default value CENTER, can be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextAlignment")]
        public string TextAlignment{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TextColor", this.TextColor);
            this.SetParamSimple(map, prefix + "BackgroundColor", this.BackgroundColor);
            this.SetParamSimple(map, prefix + "BackgroundAlpha", this.BackgroundAlpha);
            this.SetParamSimple(map, prefix + "FontSize", this.FontSize);
            this.SetParamSimple(map, prefix + "Line", this.Line);
            this.SetParamSimple(map, prefix + "LineAlignment", this.LineAlignment);
            this.SetParamSimple(map, prefix + "Position", this.Position);
            this.SetParamSimple(map, prefix + "PositionAlignment", this.PositionAlignment);
            this.SetParamSimple(map, prefix + "CueSize", this.CueSize);
            this.SetParamSimple(map, prefix + "TextAlignment", this.TextAlignment);
        }
    }
}

