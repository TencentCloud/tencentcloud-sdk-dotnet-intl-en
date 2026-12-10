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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class NetworkAccessControl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Access mode: Whitelist|Blacklist
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// List of allowlist
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrWhiteList")]
        public string[] CidrWhiteList{ get; set; }

        /// <summary>
        /// blocklist
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlackList")]
        public string[] CidrBlackList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArraySimple(map, prefix + "CidrWhiteList.", this.CidrWhiteList);
            this.SetParamArraySimple(map, prefix + "CidrBlackList.", this.CidrBlackList);
        }
    }
}

