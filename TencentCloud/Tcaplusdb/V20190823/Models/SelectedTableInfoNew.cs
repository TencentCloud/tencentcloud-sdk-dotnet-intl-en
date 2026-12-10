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

    public class SelectedTableInfoNew : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the table group where a table resides
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupId")]
        public string TableGroupId{ get; set; }

        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// Table instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableInstanceId")]
        public string TableInstanceId{ get; set; }

        /// <summary>
        /// Table description language type. Valid values: PROTO, TDR
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableIdlType")]
        public string TableIdlType{ get; set; }

        /// <summary>
        /// Table data structure type. Valid values: GENERIC, LIST
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// Number of LIST-type table elements
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListElementNum")]
        public long? ListElementNum{ get; set; }

        /// <summary>
        /// Reserved table capacity in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedVolume")]
        public long? ReservedVolume{ get; set; }

        /// <summary>
        /// Reserved table read QPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedReadQps")]
        public long? ReservedReadQps{ get; set; }

        /// <summary>
        /// Reserved table write QPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedWriteQps")]
        public long? ReservedWriteQps{ get; set; }

        /// <summary>
        /// Table remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memo")]
        public string Memo{ get; set; }

        /// <summary>
        /// Key rollback filename, which is only used for rollback
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// Key rollback file extension, which is only used for rollback
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileExtType")]
        public string FileExtType{ get; set; }

        /// <summary>
        /// Key rollback file size, which is only used for rollback
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public long? FileSize{ get; set; }

        /// <summary>
        /// Key rollback file content, which is only used for rollback
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileContent")]
        public string FileContent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableGroupId", this.TableGroupId);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "TableInstanceId", this.TableInstanceId);
            this.SetParamSimple(map, prefix + "TableIdlType", this.TableIdlType);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "ListElementNum", this.ListElementNum);
            this.SetParamSimple(map, prefix + "ReservedVolume", this.ReservedVolume);
            this.SetParamSimple(map, prefix + "ReservedReadQps", this.ReservedReadQps);
            this.SetParamSimple(map, prefix + "ReservedWriteQps", this.ReservedWriteQps);
            this.SetParamSimple(map, prefix + "Memo", this.Memo);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileExtType", this.FileExtType);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "FileContent", this.FileContent);
        }
    }
}

