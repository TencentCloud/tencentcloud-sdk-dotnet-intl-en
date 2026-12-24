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

    public class ModifyAIGWCustomGuardrailPolicyResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether this configuration synchronization is fully successful. Even if the TencentCloud API does not return Response.Error, you still need to check this value, SyncStatus, and FailedResources.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Success")]
        public bool? Success{ get; set; }

        /// <summary>
        /// <p>Updated policy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public CustomGuardrailPolicy Policy{ get; set; }

        /// <summary>
        /// <p>Business resource references successfully synchronized this time. The Modify response does not return a strict incremental difference set.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddedResources")]
        public CustomGuardrailResourceRef[] AddedResources{ get; set; }

        /// <summary>
        /// <p>Number of Route bindings removed compared with those before modification. A business resource can have multiple routes, so this number is not equal to the number of business resources.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemovedCount")]
        public long? RemovedCount{ get; set; }

        /// <summary>
        /// <p>Failed resources and reasons. If this field is not empty, configuration synchronization still needs to be processed. Do not determine that all operations are successful based on HTTP 200.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedResources")]
        public CustomGuardrailSyncFailure[] FailedResources{ get; set; }

        /// <summary>
        /// <p>Synchronization status. pending: pending synchronization. synced: this configuration synchronization is completed. partial: some resources failed. failed: failed. This field needs to be used together with FailedResources/SyncError. synced does not mean that end-to-end service verification is completed for all data plane instances.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Success", this.Success);
            this.SetParamObj(map, prefix + "Policy.", this.Policy);
            this.SetParamArrayObj(map, prefix + "AddedResources.", this.AddedResources);
            this.SetParamSimple(map, prefix + "RemovedCount", this.RemovedCount);
            this.SetParamArrayObj(map, prefix + "FailedResources.", this.FailedResources);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
        }
    }
}

