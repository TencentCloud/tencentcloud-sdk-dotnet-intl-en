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

    public class SourceLayout : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Left margin offset percentage, picture in picture range 0-99, left offset+right offset<100; Return range 0-50, left offset+right offset<100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftOffset")]
        public ulong? LeftOffset{ get; set; }

        /// <summary>
        /// The offset percentage of the right margin, picture in picture range 0-99, left offset+right offset<100; Return range 0-50, left offset+right offset<100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RightOffset")]
        public ulong? RightOffset{ get; set; }

        /// <summary>
        /// Offset percentage of bottom margin, range 0-50
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BottomOffset")]
        public ulong? BottomOffset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LeftOffset", this.LeftOffset);
            this.SetParamSimple(map, prefix + "RightOffset", this.RightOffset);
            this.SetParamSimple(map, prefix + "BottomOffset", this.BottomOffset);
        }
    }
}

