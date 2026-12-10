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

    public class CreateTablesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the cluster where to create a table
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Table creation IDL file list selected by user
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdlFiles")]
        public IdlFileInfo[] IdlFiles{ get; set; }

        /// <summary>
        /// Information list of tables to be created
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedTables")]
        public SelectedTableInfoNew[] SelectedTables{ get; set; }

        /// <summary>
        /// Table tag list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public TagInfoUnit[] ResourceTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArrayObj(map, prefix + "IdlFiles.", this.IdlFiles);
            this.SetParamArrayObj(map, prefix + "SelectedTables.", this.SelectedTables);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
        }
    }
}

