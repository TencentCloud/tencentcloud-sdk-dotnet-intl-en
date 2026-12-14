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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class UpdateLocationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Storage location name. Required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationName")]
        public string LocationName{ get; set; }

        /// <summary>
        /// List of operations for updating the location. Required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Updates")]
        public LocationUpdate[] Updates{ get; set; }

        /// <summary>
        /// Unique id of the workspace where the call is made. Required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// COS file event subscription configuration. Optional. If not set, the existing subscription remains unchanged (only effective for COS-type locations). If set, the system first resubscribes with the new configuration (overwrites for the same bucket, idempotent), and then updates the Location metadata. Used together with modify_file_event_subscription in Updates to express the on/off operation: if Updates contains this type and this field has a value, the subscription is enabled or edited; if Updates contains this type and this field is not set, the subscription is disabled; if Updates does not contain this type, the default semantics apply (not set means no change, set means overwrite).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileEventSubscription")]
        public CosEventSubscription FileEventSubscription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LocationName", this.LocationName);
            this.SetParamArrayObj(map, prefix + "Updates.", this.Updates);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamObj(map, prefix + "FileEventSubscription.", this.FileEventSubscription);
        }
    }
}

