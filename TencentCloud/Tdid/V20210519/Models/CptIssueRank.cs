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

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class CptIssueRank : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The (claim protocol type) CPT name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CptName")]
        public string CptName{ get; set; }

        /// <summary>
        /// The ranking.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rank")]
        public long? Rank{ get; set; }

        /// <summary>
        /// The number of credentials issued.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// The application name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyName")]
        public string ApplyName{ get; set; }

        /// <summary>
        /// The application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyId")]
        public ulong? ApplyId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CptName", this.CptName);
            this.SetParamSimple(map, prefix + "Rank", this.Rank);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "ApplyName", this.ApplyName);
            this.SetParamSimple(map, prefix + "ApplyId", this.ApplyId);
        }
    }
}

