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

    public class Identity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The account identifier.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountIdentifier")]
        public string AccountIdentifier{ get; set; }

        /// <summary>
        /// The chain ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainID")]
        public string ChainID{ get; set; }

        /// <summary>
        /// The DID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Did")]
        public string Did{ get; set; }

        /// <summary>
        /// The group ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public ulong? GroupId{ get; set; }

        /// <summary>
        /// The group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccountIdentifier", this.AccountIdentifier);
            this.SetParamSimple(map, prefix + "ChainID", this.ChainID);
            this.SetParamSimple(map, prefix + "Did", this.Did);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
        }
    }
}

