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

    public class MPSEraseArea : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Top-left X-axis coordinate of the region. For example, when Unit is 1, that is, using percentage as the measurement unit, 0.05 means the horizontal distance from the top-left corner of the region to the top-left corner of the entire frame is 5% of the frame width.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftTopX")]
        public float? LeftTopX{ get; set; }

        /// <summary>
        /// <p>Y-axis coordinate of the region's top-left corner. For example, when Unit is 1, meaning usage percentage, 0.1 indicates the vertical distance between the region's top-left corner and the frame's top-left corner is 10% of the screen height.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftTopY")]
        public float? LeftTopY{ get; set; }

        /// <summary>
        /// <p>X coordinate of the region's bottom-right corner. For example, when Unit is 1, using percentage as the unit, 0.75 means the horizontal distance from the bottom-right corner of the region to the upper left of the entire frame is 75% of the frame width.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RightBottomX")]
        public float? RightBottomX{ get; set; }

        /// <summary>
        /// <p>Y-coordinate of the region's bottom-right corner. For example, when Unit is 1, meaning percentage is used, 0.9 indicates the vertical distance from the bottom-right corner of the region to the upper left corner of the entire frame is 90% of the screen height.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RightBottomY")]
        public float? RightBottomY{ get; set; }

        /// <summary>
        /// <p>Coordinate unit - 1 Percentage - 2 Pixel values</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public ulong? Unit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LeftTopX", this.LeftTopX);
            this.SetParamSimple(map, prefix + "LeftTopY", this.LeftTopY);
            this.SetParamSimple(map, prefix + "RightBottomX", this.RightBottomX);
            this.SetParamSimple(map, prefix + "RightBottomY", this.RightBottomY);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
        }
    }
}

