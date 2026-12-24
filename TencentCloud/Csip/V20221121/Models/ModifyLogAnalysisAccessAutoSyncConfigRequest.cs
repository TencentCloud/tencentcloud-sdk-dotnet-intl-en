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

    public class ModifyLogAnalysisAccessAutoSyncConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Auto sync switch. true: Enables or updates the policy; false: Disables auto sync (when disabling, only Enabled is required)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>AppId of the source account used as the configuration template (required when Enabled=true; Either this or SourceMemberId, or both, must be passed in)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceAppId")]
        public ulong? SourceAppId{ get; set; }

        /// <summary>
        /// <p>Scope of target accounts for auto sync. ALL: All member accounts in the organization (including accounts newly managed later); SPECIFIED: Specified TargetAppIds + accounts newly managed later</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountScope")]
        public string AccountScope{ get; set; }

        /// <summary>
        /// <p>Sync mode. 1: Sync only accounts that are not configured; 2: Overwrite all (default: 2)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public long? SyncMode{ get; set; }

        /// <summary>
        /// <p>Whether to sync the storage language configuration as well. Default: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStorageLanguage")]
        public bool? SyncStorageLanguage{ get; set; }

        /// <summary>
        /// <p>List of AppIds of existing target members explicitly specified (optional)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIds")]
        public ulong?[] TargetAppIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "SourceAppId", this.SourceAppId);
            this.SetParamSimple(map, prefix + "AccountScope", this.AccountScope);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "SyncStorageLanguage", this.SyncStorageLanguage);
            this.SetParamArraySimple(map, prefix + "TargetAppIds.", this.TargetAppIds);
        }
    }
}

