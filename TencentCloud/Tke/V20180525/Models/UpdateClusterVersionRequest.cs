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

    public class UpdateClusterVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// The version that needs to upgrade to
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstVersion")]
        public string DstVersion{ get; set; }

        /// <summary>
        /// Cluster custom parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraArgs")]
        public ClusterExtraArgs ExtraArgs{ get; set; }

        /// <summary>
        /// The maximum tolerable number of unavailable pods
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxNotReadyPercent")]
        public float? MaxNotReadyPercent{ get; set; }

        /// <summary>
        /// Whether to skip the precheck
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipPreCheck")]
        public bool? SkipPreCheck{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "DstVersion", this.DstVersion);
            this.SetParamObj(map, prefix + "ExtraArgs.", this.ExtraArgs);
            this.SetParamSimple(map, prefix + "MaxNotReadyPercent", this.MaxNotReadyPercent);
            this.SetParamSimple(map, prefix + "SkipPreCheck", this.SkipPreCheck);
        }
    }
}

