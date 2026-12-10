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

    public class CreatePodServiceListExportJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Group account member id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Cluster CA certificate MD5 (at least one of this and PodUniqueID is required)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }

        /// <summary>
        /// <p>Unique ID of the Pod (if passed, the Pod Association Service mode is used)<br>Supplemental description: Pass at least one of this parameter and ClusterCaMD5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodUniqueID")]
        public string PodUniqueID{ get; set; }

        /// <summary>
        /// <p>Common filter criteria list. Supported filter fields:<br>Name: service name, fuzzy matching.<br>ServiceType: service type, exact matching. Values: ClusterIP, NodePort, LoadBalancer, ExternalName.<br>Namespace: namespace, exact matching.<br>SelectorLabel: Selector tag, fuzzy matching.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }

        /// <summary>
        /// <p>Export field list (export all fields if not specified)<br>Enumeration values:<br>Name: service name<br>ServiceType: service type (for example, LoadBalancer/ClusterIP)<br>Selector: Selector tag (format: key1=value1;key2=value2)<br>Namespace: namespace<br>CreateTime: creation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportFields")]
        public string[] ExportFields{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
            this.SetParamSimple(map, prefix + "PodUniqueID", this.PodUniqueID);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
            this.SetParamArraySimple(map, prefix + "ExportFields.", this.ExportFields);
        }
    }
}

