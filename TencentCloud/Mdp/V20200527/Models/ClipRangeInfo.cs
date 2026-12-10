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

namespace TencentCloud.Mdp.V20200527.Models
{
    using System.Collections.Generic;

    public class ClipRangeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The vod type is valid, the content is valid starting time, Entire and SpecifyTimeRange are optional.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Offset, valid when Type is SpecifyTimeRange.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        [System.Obsolete]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Start offset, Valid when the Type is SpecifyTimeRange.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartOffset")]
        public ulong? StartOffset{ get; set; }

        /// <summary>
        /// End offset, valid when Type is SpecifyTimeRange.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndOffset")]
        public ulong? EndOffset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "StartOffset", this.StartOffset);
            this.SetParamSimple(map, prefix + "EndOffset", this.EndOffset);
        }
    }
}

