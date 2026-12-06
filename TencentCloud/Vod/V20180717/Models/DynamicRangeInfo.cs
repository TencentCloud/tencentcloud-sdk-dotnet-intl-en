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
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class DynamicRangeInfo : AbstractModel
    {
        
        /// <summary>
        /// <p>Dynamic range information of the image.</p><p>Valid values:</p><ul><li>SDR: Standard Dynamic Range</li><li>HDR: High Dynamic Range</li><li>Unknown: The dynamic range of the video cannot be determined, for example, no recognizable HDR/SDR attributes are detected or detection fails.</li></ul>
        /// </summary>
        [JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>High dynamic range type. This parameter is valid only when Type is HDR. Currently supported values:</p><li>hdr10: hdr10 standard</li><li>hlg: hlg standard</li>
        /// </summary>
        [JsonProperty("HDRType")]
        public string HDRType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "HDRType", this.HDRType);
        }
    }
}

