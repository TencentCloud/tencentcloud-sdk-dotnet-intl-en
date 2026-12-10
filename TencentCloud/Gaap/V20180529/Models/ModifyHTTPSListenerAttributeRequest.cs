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

    public class ModifyHTTPSListenerAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Listener ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// Connection ID. This field is required if using a single connection listener.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyId")]
        public string ProxyId{ get; set; }

        /// <summary>
        /// New listener name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerName")]
        public string ListenerName{ get; set; }

        /// <summary>
        /// Type of the protocol used in the forwarding from connections to origin servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardProtocol")]
        public string ForwardProtocol{ get; set; }

        /// <summary>
        /// New listener server certificate ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public string CertificateId{ get; set; }

        /// <summary>
        /// New listener client certificate ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientCertificateId")]
        public string ClientCertificateId{ get; set; }

        /// <summary>
        /// Client certificate ID of the listener after modification, which is a new field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolyClientCertificateIds")]
        public string[] PolyClientCertificateIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "ProxyId", this.ProxyId);
            this.SetParamSimple(map, prefix + "ListenerName", this.ListenerName);
            this.SetParamSimple(map, prefix + "ForwardProtocol", this.ForwardProtocol);
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
            this.SetParamSimple(map, prefix + "ClientCertificateId", this.ClientCertificateId);
            this.SetParamArraySimple(map, prefix + "PolyClientCertificateIds.", this.PolyClientCertificateIds);
        }
    }
}

