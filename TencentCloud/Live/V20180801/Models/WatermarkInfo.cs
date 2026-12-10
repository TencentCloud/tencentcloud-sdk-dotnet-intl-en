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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class WatermarkInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Watermark ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkId")]
        public long? WatermarkId{ get; set; }

        /// <summary>
        /// Watermark image URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PictureUrl")]
        public string PictureUrl{ get; set; }

        /// <summary>
        /// Display position: X-axis offset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPosition")]
        public long? XPosition{ get; set; }

        /// <summary>
        /// Display position: Y-axis offset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPosition")]
        public long? YPosition{ get; set; }

        /// <summary>
        /// Watermark name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkName")]
        public string WatermarkName{ get; set; }

        /// <summary>
        /// Current status. 0: not used. 1: in use.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// The time when the watermark was added.
        /// Note: Beijing time (UTC+8) is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Watermark width.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// Watermark height.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WatermarkId", this.WatermarkId);
            this.SetParamSimple(map, prefix + "PictureUrl", this.PictureUrl);
            this.SetParamSimple(map, prefix + "XPosition", this.XPosition);
            this.SetParamSimple(map, prefix + "YPosition", this.YPosition);
            this.SetParamSimple(map, prefix + "WatermarkName", this.WatermarkName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
        }
    }
}

