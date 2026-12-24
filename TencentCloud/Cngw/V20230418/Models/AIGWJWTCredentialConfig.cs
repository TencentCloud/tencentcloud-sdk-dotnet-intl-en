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

    public class AIGWJWTCredentialConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Signature algorithm. Valid values: HS256, HS384, HS512, RS256, RS384, RS512, ES256, ES384, and ES512.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Algorithm")]
        public string Algorithm{ get; set; }

        /// <summary>
        /// <p>JWT consumer identifier, iss claim.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>Public key in PEM format for RS/ES. Required only when Algorithm is RS256/RS384/RS512/ES256/ES384/ES512. Leave empty for HS*.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RSAPublicKey")]
        public string RSAPublicKey{ get; set; }

        /// <summary>
        /// <p>HS symmetric key. Required only when Algorithm is HS256/HS384/HS512. Leave empty for RS/ES*.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Secret")]
        public string Secret{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Algorithm", this.Algorithm);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "RSAPublicKey", this.RSAPublicKey);
            this.SetParamSimple(map, prefix + "Secret", this.Secret);
        }
    }
}

