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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DefaultServerCertInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Server certificate ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// Certificate remark name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// Certificate type. Valid values:
        /// <li>`default`: Default certificate;</li>
        /// <li>`upload`: External certificate;</li>
        /// <li>`managed`: Tencent Cloud managed certificate.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Certificate expiration time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// Certificate Validation Time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveTime")]
        public string EffectiveTime{ get; set; }

        /// <summary>
        /// Certificate common name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonName")]
        public string CommonName{ get; set; }

        /// <summary>
        /// SAN domain of the certificate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectAltName")]
        public string[] SubjectAltName{ get; set; }

        /// <summary>
        /// Deployment status. Valid values:
        /// <li>processing: under deployment;</li>
        /// <li>deployed: deployed;</li>
        /// <li>failed: Deployment failed.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// If the Status is failed, this field returns the failure reason.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Certificate algorithm.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignAlgo")]
        public string SignAlgo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "EffectiveTime", this.EffectiveTime);
            this.SetParamSimple(map, prefix + "CommonName", this.CommonName);
            this.SetParamArraySimple(map, prefix + "SubjectAltName.", this.SubjectAltName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "SignAlgo", this.SignAlgo);
        }
    }
}

