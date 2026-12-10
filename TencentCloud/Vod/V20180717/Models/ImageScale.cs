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

    public class ImageScale : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Operation type of image scaling. Optional modes:
        /// <li>WidthFirst: Set the image width to Width and proportionally scale the height.</li>
        /// <li>HeightFirst: specify the image height as Height, and the width will be proportionally scaled.</li>
        /// <li>LongEdgeFirst: Specify the long side of the image as LongEdge, and proportionally scale the short side.</li>
        /// <li>ShortEdgeFirst: Specify the short edge of the image as ShortEdge, with long edge proportional scaling.</li>
        /// <li>Force: Ignore the aspect ratio of the original image, specify the image width as Width and height as Height, and forcefully scale the image, which may cause the target image to deform.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Height of the output image. Unit: pixel. This field is valid when Type is HeightFirst or Force.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// Width of the output image in pixels. This field is valid when Type is WidthFirst or Force.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// Long side length of the output image in pixels. This field is valid when Type is LongEdgeFirst.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LongEdge")]
        public ulong? LongEdge{ get; set; }

        /// <summary>
        /// Short side length of the output image, unit: pixel. This field is valid when Type value is ShortEdgeFirst.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortEdge")]
        public ulong? ShortEdge{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "LongEdge", this.LongEdge);
            this.SetParamSimple(map, prefix + "ShortEdge", this.ShortEdge);
        }
    }
}

