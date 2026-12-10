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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class CreateGlobalDomainACLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Domain list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainUrlList")]
        public string[] DomainUrlList{ get; set; }

        /// <summary>
        /// Domain type. Valid value: 1: Allowed; 2: Blocked.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainType")]
        public long? DomainType{ get; set; }

        /// <summary>
        /// Platform ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DomainUrlList.", this.DomainUrlList);
            this.SetParamSimple(map, prefix + "DomainType", this.DomainType);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
        }
    }
}

