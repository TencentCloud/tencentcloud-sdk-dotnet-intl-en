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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RuleContentK8sAPI : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Requested resource.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestURI")]
        public string RequestURI{ get; set; }

        /// <summary>
        /// <p>Operation type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Verb")]
        public string Verb{ get; set; }

        /// <summary>
        /// <p>User who initiated the request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestUser")]
        public string RequestUser{ get; set; }

        /// <summary>
        /// <p>User agent.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgent")]
        public string UserAgent{ get; set; }

        /// <summary>
        /// <p>Source IP.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPS")]
        public string SourceIPS{ get; set; }

        /// <summary>
        /// <p>Response status code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseStatusCode")]
        public string ResponseStatusCode{ get; set; }

        /// <summary>
        /// <p>Request data.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestObject")]
        public string RequestObject{ get; set; }

        /// <summary>
        /// <p>Response data.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseObject")]
        public string ResponseObject{ get; set; }

        /// <summary>
        /// <p>Mount a host directory.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountHostDir")]
        public string MountHostDir{ get; set; }

        /// <summary>
        /// <p>Pod name or IP.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodNameIP")]
        public string PodNameIP{ get; set; }

        /// <summary>
        /// <p>Audit log ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditID")]
        public string AuditID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RequestURI", this.RequestURI);
            this.SetParamSimple(map, prefix + "Verb", this.Verb);
            this.SetParamSimple(map, prefix + "RequestUser", this.RequestUser);
            this.SetParamSimple(map, prefix + "UserAgent", this.UserAgent);
            this.SetParamSimple(map, prefix + "SourceIPS", this.SourceIPS);
            this.SetParamSimple(map, prefix + "ResponseStatusCode", this.ResponseStatusCode);
            this.SetParamSimple(map, prefix + "RequestObject", this.RequestObject);
            this.SetParamSimple(map, prefix + "ResponseObject", this.ResponseObject);
            this.SetParamSimple(map, prefix + "MountHostDir", this.MountHostDir);
            this.SetParamSimple(map, prefix + "PodNameIP", this.PodNameIP);
            this.SetParamSimple(map, prefix + "AuditID", this.AuditID);
        }
    }
}

