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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CNAPIGwSecretKeyList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of secret keys.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeys")]
        public CNAPIGwSecretKey[] SecretKeys{ get; set; }

        /// <summary>
        /// <p>Total.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>Number of currently visible and enabled consumer private API keys that expire within 7 days. This count is based on basic filters and is not affected by pagination or the ExpirationStatus filter. It is 0 when not applicable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiringSoonCount")]
        public long? ExpiringSoonCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "SecretKeys.", this.SecretKeys);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "ExpiringSoonCount", this.ExpiringSoonCount);
        }
    }
}

