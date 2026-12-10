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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class OrgIdentity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Identity ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityId")]
        public long? IdentityId{ get; set; }

        /// <summary>
        /// Identity name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityAliasName")]
        public string IdentityAliasName{ get; set; }

        /// <summary>
        /// Description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Identity policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityPolicy")]
        public IdentityPolicy[] IdentityPolicy{ get; set; }

        /// <summary>
        /// Identity type. 1: preset; 2: custom.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityType")]
        public ulong? IdentityType{ get; set; }

        /// <summary>
        /// Update time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IdentityId", this.IdentityId);
            this.SetParamSimple(map, prefix + "IdentityAliasName", this.IdentityAliasName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "IdentityPolicy.", this.IdentityPolicy);
            this.SetParamSimple(map, prefix + "IdentityType", this.IdentityType);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

