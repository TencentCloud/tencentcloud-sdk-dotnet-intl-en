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

    public class UpdateFolderRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Folder to update</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Folder")]
        public FolderLocator Folder{ get; set; }

        /// <summary>
        /// <p>Operation type</p><p>Enumeration values:</p><ul><li>1: Rename</li><li>2: Move</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationType")]
        public string OperationType{ get; set; }

        /// <summary>
        /// <p>New file name. This parameter is valid only when OperationType = 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FolderName")]
        public string FolderName{ get; set; }

        /// <summary>
        /// <p>Destination folder to move to. This parameter is valid only when OperationType = 2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetParent")]
        public FolderLocator TargetParent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamObj(map, prefix + "Folder.", this.Folder);
            this.SetParamSimple(map, prefix + "OperationType", this.OperationType);
            this.SetParamSimple(map, prefix + "FolderName", this.FolderName);
            this.SetParamObj(map, prefix + "TargetParent.", this.TargetParent);
        }
    }
}

