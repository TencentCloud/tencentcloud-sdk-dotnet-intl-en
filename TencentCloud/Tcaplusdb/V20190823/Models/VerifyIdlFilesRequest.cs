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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class VerifyIdlFilesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the cluster where to create a table
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// ID of the table group where to create a table
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupId")]
        public string TableGroupId{ get; set; }

        /// <summary>
        /// List of information of uploaded IDL files. Either this parameter or `NewIdlFiles` must be present
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistingIdlFiles")]
        public IdlFileInfo[] ExistingIdlFiles{ get; set; }

        /// <summary>
        /// List of information of IDL files to be uploaded. Either this parameter or `ExistingIdlFiles` must be present
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewIdlFiles")]
        public IdlFileInfo[] NewIdlFiles{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "TableGroupId", this.TableGroupId);
            this.SetParamArrayObj(map, prefix + "ExistingIdlFiles.", this.ExistingIdlFiles);
            this.SetParamArrayObj(map, prefix + "NewIdlFiles.", this.NewIdlFiles);
        }
    }
}

