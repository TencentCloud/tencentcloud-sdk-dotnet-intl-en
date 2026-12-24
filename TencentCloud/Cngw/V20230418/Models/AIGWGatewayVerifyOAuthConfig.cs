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

    public class AIGWGatewayVerifyOAuthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Token verification method.</p><p>Valid values:</p><ul><li>JWTJWKS: JWTJWKS</li><li>Introspection: Introspection</li></ul><p>After switching the method, fields specific to the other method do not take effect.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyMethod")]
        public string VerifyMethod{ get; set; }

        /// <summary>
        /// <p>Token issuer, used to verify iss. Required when VerifyMethod=JWTJWKS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Issuer")]
        public string Issuer{ get; set; }

        /// <summary>
        /// <p>JWKS URL.</p><p>Input restrictions: required when VerifyMethod=JWTJWKS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JwksUri")]
        public string JwksUri{ get; set; }

        /// <summary>
        /// <p>Verifies aud.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audience")]
        public string Audience{ get; set; }

        /// <summary>
        /// <p>JWKS cache duration in seconds. Default value: 3600. Must be greater than 0.</p><p>Default value: 3600</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JwksCacheTtl")]
        public ulong? JwksCacheTtl{ get; set; }

        /// <summary>
        /// <p>Token introspection endpoint.</p><p>Input restrictions: required when VerifyMethod=Introspection.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionEndpoint")]
        public string IntrospectionEndpoint{ get; set; }

        /// <summary>
        /// <p>Client ID used to call the introspection endpoint.</p><p>Input restrictions: required when VerifyMethod=Introspection.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionClientId")]
        public string IntrospectionClientId{ get; set; }

        /// <summary>
        /// <p>Client Secret used to call the introspection endpoint.</p><p>Input restrictions: required when VerifyMethod=Introspection.</p><p>Encrypted for storage. Masked in queries regardless of the Enable status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionClientSecret")]
        public string IntrospectionClientSecret{ get; set; }

        /// <summary>
        /// <p>Introspection result cache duration in seconds.</p><p>Default value: 60</p><p>0 indicates no caching.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionCacheTtl")]
        public ulong? IntrospectionCacheTtl{ get; set; }

        /// <summary>
        /// <p>Comma-separated scope allowlist. The token must match one of the scopes; otherwise, 401 is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeWhitelist")]
        public string ScopeWhitelist{ get; set; }

        /// <summary>
        /// <p>Header name from which the caller token is read.</p><p>Default value: Authorization</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenHeader")]
        public string TokenHeader{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VerifyMethod", this.VerifyMethod);
            this.SetParamSimple(map, prefix + "Issuer", this.Issuer);
            this.SetParamSimple(map, prefix + "JwksUri", this.JwksUri);
            this.SetParamSimple(map, prefix + "Audience", this.Audience);
            this.SetParamSimple(map, prefix + "JwksCacheTtl", this.JwksCacheTtl);
            this.SetParamSimple(map, prefix + "IntrospectionEndpoint", this.IntrospectionEndpoint);
            this.SetParamSimple(map, prefix + "IntrospectionClientId", this.IntrospectionClientId);
            this.SetParamSimple(map, prefix + "IntrospectionClientSecret", this.IntrospectionClientSecret);
            this.SetParamSimple(map, prefix + "IntrospectionCacheTtl", this.IntrospectionCacheTtl);
            this.SetParamSimple(map, prefix + "ScopeWhitelist", this.ScopeWhitelist);
            this.SetParamSimple(map, prefix + "TokenHeader", this.TokenHeader);
        }
    }
}

