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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DisableControlPlaneLogsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Cluster type. currently only support tke.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// Component name list. currently supports cluster-autoscaler, kapenter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentNames")]
        public string[] ComponentNames{ get; set; }

        /// <summary>
        /// Specifies whether to delete the logset and topic. if the logset and topic are in use by other collection rules, they will not be deleted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteLogSetAndTopic")]
        public bool? DeleteLogSetAndTopic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamArraySimple(map, prefix + "ComponentNames.", this.ComponentNames);
            this.SetParamSimple(map, prefix + "DeleteLogSetAndTopic", this.DeleteLogSetAndTopic);
        }
    }
}

