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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ModifyBootScriptRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// EMR instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Bootstrap script type. Valid values: resourceAfter, clusterAfter, and clusterBefore.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BootType")]
        public string BootType{ get; set; }

        /// <summary>
        /// Specific changes to the bootstrap script. If it is left empty, no bootstrap script is configured for the WhenRun timing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreExecutedFileSettings")]
        public PreExecuteFileSetting[] PreExecutedFileSettings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "BootType", this.BootType);
            this.SetParamArrayObj(map, prefix + "PreExecutedFileSettings.", this.PreExecutedFileSettings);
        }
    }
}

