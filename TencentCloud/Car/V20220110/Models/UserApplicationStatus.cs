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

namespace TencentCloud.Car.V20220110.Models
{
    using System.Collections.Generic;

    public class UserApplicationStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// Application running status (ApplicationDeleting: application deletion in progress; ApplicationCreateFail: application creation failed; ApplicationCreating: application creation in progress; ApplicationRunning: normal running; ApplicationNoConfigured: main execution program path not configured; ApplicationNoPackage: no available package).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationRunStatus")]
        public string ApplicationRunStatus{ get; set; }

        /// <summary>
        /// Application update status (ApplicationUpdateCreating: version creation in progress; ApplicationUpdateCreateFail: version creation failed; ApplicationUpdateNoReleased: version to be released; ApplicationUpdateReleased: version release completed; ApplicationUpdateNormal: none).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationUpdateStatus")]
        public string ApplicationUpdateStatus{ get; set; }

        /// <summary>
        /// Application update progress.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationUpdateProgress")]
        public long? ApplicationUpdateProgress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApplicationRunStatus", this.ApplicationRunStatus);
            this.SetParamSimple(map, prefix + "ApplicationUpdateStatus", this.ApplicationUpdateStatus);
            this.SetParamSimple(map, prefix + "ApplicationUpdateProgress", this.ApplicationUpdateProgress);
        }
    }
}

