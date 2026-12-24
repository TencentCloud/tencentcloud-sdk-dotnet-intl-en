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

    public class CustomGuardrailAuthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Valid authentication types are none, api_key, hmac, and oauth2. When modifying, existing credentials can continue to be used if omitted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public string AuthType{ get; set; }

        /// <summary>
        /// <p>Authentication Header name for the api_key mode, for example, X-Audit-Key or Authorization. It must be a valid Header name. Reserved names such as Content-Type, Accept, or names with the x-cngw-audit- prefix cannot be used. Headers that affect HTTP protocol semantics, such as Host and Content-Length, are not recommended.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderName")]
        public string HeaderName{ get; set; }

        /// <summary>
        /// <p>Read-only: Whether the review engine authentication key has been saved. The key itself is not returned. This field does not need to be passed back when modifying.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasApiKey")]
        public bool? HasApiKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "HeaderName", this.HeaderName);
            this.SetParamSimple(map, prefix + "HasApiKey", this.HasApiKey);
        }
    }
}

