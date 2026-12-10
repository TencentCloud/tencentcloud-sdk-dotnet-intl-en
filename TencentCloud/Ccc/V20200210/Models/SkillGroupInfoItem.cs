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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class SkillGroupInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Skill group id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillGroupId")]
        public long? SkillGroupId{ get; set; }

        /// <summary>
        /// Skill group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillGroupName")]
        public string SkillGroupName{ get; set; }

        /// <summary>
        /// (Deprecated) type: im, tel, all (full media).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Session allocation policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutePolicy")]
        public string RoutePolicy{ get; set; }

        /// <summary>
        /// Whether the session is allocated to the last serviced agent first.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsingLastSeat")]
        public long? UsingLastSeat{ get; set; }

        /// <summary>
        /// Maximum concurrency number of single client service (default 1 for telephone type).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }

        /// <summary>
        /// Last modification time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastModifyTimestamp")]
        public long? LastModifyTimestamp{ get; set; }

        /// <summary>
        /// Skill group type 0-cell phone, 1-online, 3-audio, 4-video.	.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillGroupType")]
        public long? SkillGroupType{ get; set; }

        /// <summary>
        /// Intra-Skill group line number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// Specifies whether to enable simultaneous ring.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RingAll")]
        public bool? RingAll{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SkillGroupId", this.SkillGroupId);
            this.SetParamSimple(map, prefix + "SkillGroupName", this.SkillGroupName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "RoutePolicy", this.RoutePolicy);
            this.SetParamSimple(map, prefix + "UsingLastSeat", this.UsingLastSeat);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "LastModifyTimestamp", this.LastModifyTimestamp);
            this.SetParamSimple(map, prefix + "SkillGroupType", this.SkillGroupType);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "RingAll", this.RingAll);
        }
    }
}

