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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class ModifyCertificateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Listener instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// Domain name whose certificate needs to be modified
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// New server certificate ID:
        /// If CertificateId=default, using the listener certificate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public string CertificateId{ get; set; }

        /// <summary>
        /// New client certificate ID:
        /// If ClientCertificateId=default, using the listener certificate.
        /// This parameter is required only when the mutual authentication is adopted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientCertificateId")]
        public string ClientCertificateId{ get; set; }

        /// <summary>
        /// List of new IDs of multiple client certificates, where:
        /// This parameter or the `ClientCertificateId` parameter is required for mutual authentication only.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolyClientCertificateIds")]
        public string[] PolyClientCertificateIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
            this.SetParamSimple(map, prefix + "ClientCertificateId", this.ClientCertificateId);
            this.SetParamArraySimple(map, prefix + "PolyClientCertificateIds.", this.PolyClientCertificateIds);
        }
    }
}

