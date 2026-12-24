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

    public class AIGWOIDCAuthPluginConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Target audience.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audience")]
        public string Audience{ get; set; }

        /// <summary>
        /// <p>Whether it is BearerOnly.</p><p>Currently, it can only be true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BearerOnly")]
        public bool? BearerOnly{ get; set; }

        /// <summary>
        /// <p>Authorization scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scopes")]
        public string[] Scopes{ get; set; }

        /// <summary>
        /// <p>Consumer identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerClaim")]
        public string ConsumerClaim{ get; set; }

        /// <summary>
        /// <p>Authentication realm.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Realm")]
        public string Realm{ get; set; }

        /// <summary>
        /// <p>Timeout period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Token endpoint authentication method.</p><p>Valid values:</p><ul><li>client_secret_post: client_secret_post</li><li>client_secret_basic: client_secret_basic</li><li>private_key_jwt: private_key_jwt</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenEndpointAuthMethod")]
        public string TokenEndpointAuthMethod{ get; set; }

        /// <summary>
        /// <p>Token introspection endpoint.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionEndpoint")]
        public string IntrospectionEndpoint{ get; set; }

        /// <summary>
        /// <p>Token introspection endpoint authentication method.</p><p>Valid values:</p><ul><li>client_secret_basic: client_secret_basic</li><li>client_secret_post: client_secret_post</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntrospectionEndpointAuthMethod")]
        public string IntrospectionEndpointAuthMethod{ get; set; }

        /// <summary>
        /// <p>Issuer URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuerURL")]
        public string IssuerURL{ get; set; }

        /// <summary>
        /// <p>Client ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

        /// <summary>
        /// <p>Client secret.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientSecret")]
        public string ClientSecret{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Audience", this.Audience);
            this.SetParamSimple(map, prefix + "BearerOnly", this.BearerOnly);
            this.SetParamArraySimple(map, prefix + "Scopes.", this.Scopes);
            this.SetParamSimple(map, prefix + "ConsumerClaim", this.ConsumerClaim);
            this.SetParamSimple(map, prefix + "Realm", this.Realm);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "TokenEndpointAuthMethod", this.TokenEndpointAuthMethod);
            this.SetParamSimple(map, prefix + "IntrospectionEndpoint", this.IntrospectionEndpoint);
            this.SetParamSimple(map, prefix + "IntrospectionEndpointAuthMethod", this.IntrospectionEndpointAuthMethod);
            this.SetParamSimple(map, prefix + "IssuerURL", this.IssuerURL);
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamSimple(map, prefix + "ClientSecret", this.ClientSecret);
        }
    }
}

