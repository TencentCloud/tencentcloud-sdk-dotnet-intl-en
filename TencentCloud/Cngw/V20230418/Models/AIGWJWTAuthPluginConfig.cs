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

    public class AIGWJWTAuthPluginConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of signed header names.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderNames")]
        public string[] HeaderNames{ get; set; }

        /// <summary>
        /// <p>List of signed cookie names.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CookieNames")]
        public string[] CookieNames{ get; set; }

        /// <summary>
        /// <p>List of signed URL parameter names.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URIParamNames")]
        public string[] URIParamNames{ get; set; }

        /// <summary>
        /// <p>Consumer identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyClaimName")]
        public string KeyClaimName{ get; set; }

        /// <summary>
        /// <p>Standard consumer validation.</p><p>Enumeration values:</p><ul><li>exp: exp</li><li>nbf: nbf</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClaimsToVerify")]
        public string[] ClaimsToVerify{ get; set; }

        /// <summary>
        /// <p>Maximum validity period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaximumExpiration")]
        public long? MaximumExpiration{ get; set; }

        /// <summary>
        /// <p>Whether Base64 encoding is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretIsBase64")]
        public bool? SecretIsBase64{ get; set; }

        /// <summary>
        /// <p>CORS preflight verification.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunOnPreFlight")]
        public bool? RunOnPreFlight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "HeaderNames.", this.HeaderNames);
            this.SetParamArraySimple(map, prefix + "CookieNames.", this.CookieNames);
            this.SetParamArraySimple(map, prefix + "URIParamNames.", this.URIParamNames);
            this.SetParamSimple(map, prefix + "KeyClaimName", this.KeyClaimName);
            this.SetParamArraySimple(map, prefix + "ClaimsToVerify.", this.ClaimsToVerify);
            this.SetParamSimple(map, prefix + "MaximumExpiration", this.MaximumExpiration);
            this.SetParamSimple(map, prefix + "SecretIsBase64", this.SecretIsBase64);
            this.SetParamSimple(map, prefix + "RunOnPreFlight", this.RunOnPreFlight);
        }
    }
}

