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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class WorkflowPermission : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Target type (user: user, role: role).
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionTargetType")]
        public string PermissionTargetType{ get; set; }

        /// <summary>
        /// id array of the authorization target (userId/roleId).
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionTargetId")]
        public string PermissionTargetId{ get; set; }

        /// <summary>
        /// Authorization permission type array (CAN_VIEW/CAN_RUN/CAN_EDIT/CAN_MANAGE, currently only support CAN_MANAGE).
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionTypeList")]
        public string[] PermissionTypeList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PermissionTargetType", this.PermissionTargetType);
            this.SetParamSimple(map, prefix + "PermissionTargetId", this.PermissionTargetId);
            this.SetParamArraySimple(map, prefix + "PermissionTypeList.", this.PermissionTypeList);
        }
    }
}

