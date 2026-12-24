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

    public class AutoSecretKey : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Secret key name, 2-60 characters.</p><p>The character set is the same as that in "Key Management-Create Key" (Chinese, English, digits, underscores, and hyphens). The -share suffix is not allowed, and duplicate names are not allowed within the same gateway.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Secret key description. Length ≤ 200. Can be empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Validity configuration for consumer private API keys. Supported only when the gateway version is &gt;= 3.9.9. If omitted, the default is 90 days in Asia/Shanghai (subject to server-side policy limits). For older versions, omission still means permanent, while explicitly passing this parameter is rejected. Cannot be null. Client-side expiration timestamps are not accepted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Validity")]
        public APIKeyValidity Validity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "Validity.", this.Validity);
        }
    }
}

