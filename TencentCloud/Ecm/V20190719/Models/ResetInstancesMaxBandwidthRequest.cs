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

namespace TencentCloud.Ecm.V20190719.Models
{
    using System.Collections.Generic;

    public class ResetInstancesMaxBandwidthRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of IDs of the instances for which to reset the bandwidth cap. You can request up to 100 instances in a region at a time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdSet")]
        public string[] InstanceIdSet{ get; set; }

        /// <summary>
        /// Modified outbound bandwidth cap.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBandwidthOut")]
        public long? MaxBandwidthOut{ get; set; }

        /// <summary>
        /// Modified inbound bandwidth cap.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBandwidthIn")]
        public long? MaxBandwidthIn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "InstanceIdSet.", this.InstanceIdSet);
            this.SetParamSimple(map, prefix + "MaxBandwidthOut", this.MaxBandwidthOut);
            this.SetParamSimple(map, prefix + "MaxBandwidthIn", this.MaxBandwidthIn);
        }
    }
}

